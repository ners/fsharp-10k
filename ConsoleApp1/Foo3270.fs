namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3270 =
    | Foo of Foo3269
    | Bar

[<RequireQualifiedAccess>]
module Foo3270 =
    let foo: Foo3270 = Foo3270.Foo Foo3269.foo

    let tryGetFoo (foo: Foo3270) : Foo3269 option =
        match foo with
        | Foo3270.Foo foo -> Some foo
        | Foo3270.Bar -> None
