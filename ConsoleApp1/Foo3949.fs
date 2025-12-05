namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3949 =
    | Foo of Foo3948
    | Bar

[<RequireQualifiedAccess>]
module Foo3949 =
    let foo: Foo3949 = Foo3949.Foo Foo3948.foo

    let tryGetFoo (foo: Foo3949) : Foo3948 option =
        match foo with
        | Foo3949.Foo foo -> Some foo
        | Foo3949.Bar -> None
