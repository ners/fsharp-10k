namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8159 =
    | Foo of Foo8158
    | Bar

[<RequireQualifiedAccess>]
module Foo8159 =
    let foo: Foo8159 = Foo8159.Foo Foo8158.foo

    let tryGetFoo (foo: Foo8159) : Foo8158 option =
        match foo with
        | Foo8159.Foo foo -> Some foo
        | Foo8159.Bar -> None
