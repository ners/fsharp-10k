namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3123 =
    | Foo of Foo3122
    | Bar

[<RequireQualifiedAccess>]
module Foo3123 =
    let foo: Foo3123 = Foo3123.Foo Foo3122.foo

    let tryGetFoo (foo: Foo3123) : Foo3122 option =
        match foo with
        | Foo3123.Foo foo -> Some foo
        | Foo3123.Bar -> None
