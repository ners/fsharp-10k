namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8202 =
    | Foo of Foo8201
    | Bar

[<RequireQualifiedAccess>]
module Foo8202 =
    let foo: Foo8202 = Foo8202.Foo Foo8201.foo

    let tryGetFoo (foo: Foo8202) : Foo8201 option =
        match foo with
        | Foo8202.Foo foo -> Some foo
        | Foo8202.Bar -> None
