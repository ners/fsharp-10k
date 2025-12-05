namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8030 =
    | Foo of Foo8029
    | Bar

[<RequireQualifiedAccess>]
module Foo8030 =
    let foo: Foo8030 = Foo8030.Foo Foo8029.foo

    let tryGetFoo (foo: Foo8030) : Foo8029 option =
        match foo with
        | Foo8030.Foo foo -> Some foo
        | Foo8030.Bar -> None
