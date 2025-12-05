namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo529 =
    | Foo of Foo528
    | Bar

[<RequireQualifiedAccess>]
module Foo529 =
    let foo: Foo529 = Foo529.Foo Foo528.foo

    let tryGetFoo (foo: Foo529) : Foo528 option =
        match foo with
        | Foo529.Foo foo -> Some foo
        | Foo529.Bar -> None
