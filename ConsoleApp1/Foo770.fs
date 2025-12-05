namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo770 =
    | Foo of Foo769
    | Bar

[<RequireQualifiedAccess>]
module Foo770 =
    let foo: Foo770 = Foo770.Foo Foo769.foo

    let tryGetFoo (foo: Foo770) : Foo769 option =
        match foo with
        | Foo770.Foo foo -> Some foo
        | Foo770.Bar -> None
