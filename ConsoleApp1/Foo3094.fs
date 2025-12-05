namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3094 =
    | Foo of Foo3093
    | Bar

[<RequireQualifiedAccess>]
module Foo3094 =
    let foo: Foo3094 = Foo3094.Foo Foo3093.foo

    let tryGetFoo (foo: Foo3094) : Foo3093 option =
        match foo with
        | Foo3094.Foo foo -> Some foo
        | Foo3094.Bar -> None
