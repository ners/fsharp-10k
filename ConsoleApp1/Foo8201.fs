namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8201 =
    | Foo of Foo8200
    | Bar

[<RequireQualifiedAccess>]
module Foo8201 =
    let foo: Foo8201 = Foo8201.Foo Foo8200.foo

    let tryGetFoo (foo: Foo8201) : Foo8200 option =
        match foo with
        | Foo8201.Foo foo -> Some foo
        | Foo8201.Bar -> None
