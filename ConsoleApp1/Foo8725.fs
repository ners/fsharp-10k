namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8725 =
    | Foo of Foo8724
    | Bar

[<RequireQualifiedAccess>]
module Foo8725 =
    let foo: Foo8725 = Foo8725.Foo Foo8724.foo

    let tryGetFoo (foo: Foo8725) : Foo8724 option =
        match foo with
        | Foo8725.Foo foo -> Some foo
        | Foo8725.Bar -> None
