namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5525 =
    | Foo of Foo5524
    | Bar

[<RequireQualifiedAccess>]
module Foo5525 =
    let foo: Foo5525 = Foo5525.Foo Foo5524.foo

    let tryGetFoo (foo: Foo5525) : Foo5524 option =
        match foo with
        | Foo5525.Foo foo -> Some foo
        | Foo5525.Bar -> None
