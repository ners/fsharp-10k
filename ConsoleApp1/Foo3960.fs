namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3960 =
    | Foo of Foo3959
    | Bar

[<RequireQualifiedAccess>]
module Foo3960 =
    let foo: Foo3960 = Foo3960.Foo Foo3959.foo

    let tryGetFoo (foo: Foo3960) : Foo3959 option =
        match foo with
        | Foo3960.Foo foo -> Some foo
        | Foo3960.Bar -> None
