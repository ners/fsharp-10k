namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5383 =
    | Foo of Foo5382
    | Bar

[<RequireQualifiedAccess>]
module Foo5383 =
    let foo: Foo5383 = Foo5383.Foo Foo5382.foo

    let tryGetFoo (foo: Foo5383) : Foo5382 option =
        match foo with
        | Foo5383.Foo foo -> Some foo
        | Foo5383.Bar -> None
