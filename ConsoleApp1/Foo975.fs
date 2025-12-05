namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo975 =
    | Foo of Foo974
    | Bar

[<RequireQualifiedAccess>]
module Foo975 =
    let foo: Foo975 = Foo975.Foo Foo974.foo

    let tryGetFoo (foo: Foo975) : Foo974 option =
        match foo with
        | Foo975.Foo foo -> Some foo
        | Foo975.Bar -> None
