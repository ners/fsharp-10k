namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3891 =
    | Foo of Foo3890
    | Bar

[<RequireQualifiedAccess>]
module Foo3891 =
    let foo: Foo3891 = Foo3891.Foo Foo3890.foo

    let tryGetFoo (foo: Foo3891) : Foo3890 option =
        match foo with
        | Foo3891.Foo foo -> Some foo
        | Foo3891.Bar -> None
