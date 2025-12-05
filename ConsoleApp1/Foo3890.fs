namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3890 =
    | Foo of Foo3889
    | Bar

[<RequireQualifiedAccess>]
module Foo3890 =
    let foo: Foo3890 = Foo3890.Foo Foo3889.foo

    let tryGetFoo (foo: Foo3890) : Foo3889 option =
        match foo with
        | Foo3890.Foo foo -> Some foo
        | Foo3890.Bar -> None
