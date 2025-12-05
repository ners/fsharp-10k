namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8997 =
    | Foo of Foo8996
    | Bar

[<RequireQualifiedAccess>]
module Foo8997 =
    let foo: Foo8997 = Foo8997.Foo Foo8996.foo

    let tryGetFoo (foo: Foo8997) : Foo8996 option =
        match foo with
        | Foo8997.Foo foo -> Some foo
        | Foo8997.Bar -> None
