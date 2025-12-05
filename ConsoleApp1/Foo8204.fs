namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8204 =
    | Foo of Foo8203
    | Bar

[<RequireQualifiedAccess>]
module Foo8204 =
    let foo: Foo8204 = Foo8204.Foo Foo8203.foo

    let tryGetFoo (foo: Foo8204) : Foo8203 option =
        match foo with
        | Foo8204.Foo foo -> Some foo
        | Foo8204.Bar -> None
