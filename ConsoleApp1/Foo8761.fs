namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8761 =
    | Foo of Foo8760
    | Bar

[<RequireQualifiedAccess>]
module Foo8761 =
    let foo: Foo8761 = Foo8761.Foo Foo8760.foo

    let tryGetFoo (foo: Foo8761) : Foo8760 option =
        match foo with
        | Foo8761.Foo foo -> Some foo
        | Foo8761.Bar -> None
