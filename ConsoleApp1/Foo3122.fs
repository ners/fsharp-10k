namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3122 =
    | Foo of Foo3121
    | Bar

[<RequireQualifiedAccess>]
module Foo3122 =
    let foo: Foo3122 = Foo3122.Foo Foo3121.foo

    let tryGetFoo (foo: Foo3122) : Foo3121 option =
        match foo with
        | Foo3122.Foo foo -> Some foo
        | Foo3122.Bar -> None
