namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6416 =
    | Foo of Foo6415
    | Bar

[<RequireQualifiedAccess>]
module Foo6416 =
    let foo: Foo6416 = Foo6416.Foo Foo6415.foo

    let tryGetFoo (foo: Foo6416) : Foo6415 option =
        match foo with
        | Foo6416.Foo foo -> Some foo
        | Foo6416.Bar -> None
