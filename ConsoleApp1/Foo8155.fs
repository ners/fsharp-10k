namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8155 =
    | Foo of Foo8154
    | Bar

[<RequireQualifiedAccess>]
module Foo8155 =
    let foo: Foo8155 = Foo8155.Foo Foo8154.foo

    let tryGetFoo (foo: Foo8155) : Foo8154 option =
        match foo with
        | Foo8155.Foo foo -> Some foo
        | Foo8155.Bar -> None
