namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3202 =
    | Foo of Foo3201
    | Bar

[<RequireQualifiedAccess>]
module Foo3202 =
    let foo: Foo3202 = Foo3202.Foo Foo3201.foo

    let tryGetFoo (foo: Foo3202) : Foo3201 option =
        match foo with
        | Foo3202.Foo foo -> Some foo
        | Foo3202.Bar -> None
