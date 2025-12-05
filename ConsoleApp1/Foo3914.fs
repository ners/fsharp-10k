namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3914 =
    | Foo of Foo3913
    | Bar

[<RequireQualifiedAccess>]
module Foo3914 =
    let foo: Foo3914 = Foo3914.Foo Foo3913.foo

    let tryGetFoo (foo: Foo3914) : Foo3913 option =
        match foo with
        | Foo3914.Foo foo -> Some foo
        | Foo3914.Bar -> None
