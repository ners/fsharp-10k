namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8147 =
    | Foo of Foo8146
    | Bar

[<RequireQualifiedAccess>]
module Foo8147 =
    let foo: Foo8147 = Foo8147.Foo Foo8146.foo

    let tryGetFoo (foo: Foo8147) : Foo8146 option =
        match foo with
        | Foo8147.Foo foo -> Some foo
        | Foo8147.Bar -> None
