namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3963 =
    | Foo of Foo3962
    | Bar

[<RequireQualifiedAccess>]
module Foo3963 =
    let foo: Foo3963 = Foo3963.Foo Foo3962.foo

    let tryGetFoo (foo: Foo3963) : Foo3962 option =
        match foo with
        | Foo3963.Foo foo -> Some foo
        | Foo3963.Bar -> None
