namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3844 =
    | Foo of Foo3843
    | Bar

[<RequireQualifiedAccess>]
module Foo3844 =
    let foo: Foo3844 = Foo3844.Foo Foo3843.foo

    let tryGetFoo (foo: Foo3844) : Foo3843 option =
        match foo with
        | Foo3844.Foo foo -> Some foo
        | Foo3844.Bar -> None
