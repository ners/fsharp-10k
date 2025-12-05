namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo771 =
    | Foo of Foo770
    | Bar

[<RequireQualifiedAccess>]
module Foo771 =
    let foo: Foo771 = Foo771.Foo Foo770.foo

    let tryGetFoo (foo: Foo771) : Foo770 option =
        match foo with
        | Foo771.Foo foo -> Some foo
        | Foo771.Bar -> None
