namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8118 =
    | Foo of Foo8117
    | Bar

[<RequireQualifiedAccess>]
module Foo8118 =
    let foo: Foo8118 = Foo8118.Foo Foo8117.foo

    let tryGetFoo (foo: Foo8118) : Foo8117 option =
        match foo with
        | Foo8118.Foo foo -> Some foo
        | Foo8118.Bar -> None
