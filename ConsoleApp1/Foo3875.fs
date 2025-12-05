namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3875 =
    | Foo of Foo3874
    | Bar

[<RequireQualifiedAccess>]
module Foo3875 =
    let foo: Foo3875 = Foo3875.Foo Foo3874.foo

    let tryGetFoo (foo: Foo3875) : Foo3874 option =
        match foo with
        | Foo3875.Foo foo -> Some foo
        | Foo3875.Bar -> None
