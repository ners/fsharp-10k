namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo909 =
    | Foo of Foo908
    | Bar

[<RequireQualifiedAccess>]
module Foo909 =
    let foo: Foo909 = Foo909.Foo Foo908.foo

    let tryGetFoo (foo: Foo909) : Foo908 option =
        match foo with
        | Foo909.Foo foo -> Some foo
        | Foo909.Bar -> None
