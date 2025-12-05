namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2525 =
    | Foo of Foo2524
    | Bar

[<RequireQualifiedAccess>]
module Foo2525 =
    let foo: Foo2525 = Foo2525.Foo Foo2524.foo

    let tryGetFoo (foo: Foo2525) : Foo2524 option =
        match foo with
        | Foo2525.Foo foo -> Some foo
        | Foo2525.Bar -> None
