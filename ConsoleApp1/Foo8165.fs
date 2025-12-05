namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8165 =
    | Foo of Foo8164
    | Bar

[<RequireQualifiedAccess>]
module Foo8165 =
    let foo: Foo8165 = Foo8165.Foo Foo8164.foo

    let tryGetFoo (foo: Foo8165) : Foo8164 option =
        match foo with
        | Foo8165.Foo foo -> Some foo
        | Foo8165.Bar -> None
