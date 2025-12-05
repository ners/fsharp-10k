namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9322 =
    | Foo of Foo9321
    | Bar

[<RequireQualifiedAccess>]
module Foo9322 =
    let foo: Foo9322 = Foo9322.Foo Foo9321.foo

    let tryGetFoo (foo: Foo9322) : Foo9321 option =
        match foo with
        | Foo9322.Foo foo -> Some foo
        | Foo9322.Bar -> None
