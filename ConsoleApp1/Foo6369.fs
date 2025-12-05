namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6369 =
    | Foo of Foo6368
    | Bar

[<RequireQualifiedAccess>]
module Foo6369 =
    let foo: Foo6369 = Foo6369.Foo Foo6368.foo

    let tryGetFoo (foo: Foo6369) : Foo6368 option =
        match foo with
        | Foo6369.Foo foo -> Some foo
        | Foo6369.Bar -> None
