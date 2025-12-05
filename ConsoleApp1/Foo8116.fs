namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8116 =
    | Foo of Foo8115
    | Bar

[<RequireQualifiedAccess>]
module Foo8116 =
    let foo: Foo8116 = Foo8116.Foo Foo8115.foo

    let tryGetFoo (foo: Foo8116) : Foo8115 option =
        match foo with
        | Foo8116.Foo foo -> Some foo
        | Foo8116.Bar -> None
