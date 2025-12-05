namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3172 =
    | Foo of Foo3171
    | Bar

[<RequireQualifiedAccess>]
module Foo3172 =
    let foo: Foo3172 = Foo3172.Foo Foo3171.foo

    let tryGetFoo (foo: Foo3172) : Foo3171 option =
        match foo with
        | Foo3172.Foo foo -> Some foo
        | Foo3172.Bar -> None
