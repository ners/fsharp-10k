namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3173 =
    | Foo of Foo3172
    | Bar

[<RequireQualifiedAccess>]
module Foo3173 =
    let foo: Foo3173 = Foo3173.Foo Foo3172.foo

    let tryGetFoo (foo: Foo3173) : Foo3172 option =
        match foo with
        | Foo3173.Foo foo -> Some foo
        | Foo3173.Bar -> None
