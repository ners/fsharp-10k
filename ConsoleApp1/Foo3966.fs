namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3966 =
    | Foo of Foo3965
    | Bar

[<RequireQualifiedAccess>]
module Foo3966 =
    let foo: Foo3966 = Foo3966.Foo Foo3965.foo

    let tryGetFoo (foo: Foo3966) : Foo3965 option =
        match foo with
        | Foo3966.Foo foo -> Some foo
        | Foo3966.Bar -> None
