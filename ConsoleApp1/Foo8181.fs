namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8181 =
    | Foo of Foo8180
    | Bar

[<RequireQualifiedAccess>]
module Foo8181 =
    let foo: Foo8181 = Foo8181.Foo Foo8180.foo

    let tryGetFoo (foo: Foo8181) : Foo8180 option =
        match foo with
        | Foo8181.Foo foo -> Some foo
        | Foo8181.Bar -> None
