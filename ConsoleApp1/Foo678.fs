namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo678 =
    | Foo of Foo677
    | Bar

[<RequireQualifiedAccess>]
module Foo678 =
    let foo: Foo678 = Foo678.Foo Foo677.foo

    let tryGetFoo (foo: Foo678) : Foo677 option =
        match foo with
        | Foo678.Foo foo -> Some foo
        | Foo678.Bar -> None
