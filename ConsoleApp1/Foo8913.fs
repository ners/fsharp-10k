namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8913 =
    | Foo of Foo8912
    | Bar

[<RequireQualifiedAccess>]
module Foo8913 =
    let foo: Foo8913 = Foo8913.Foo Foo8912.foo

    let tryGetFoo (foo: Foo8913) : Foo8912 option =
        match foo with
        | Foo8913.Foo foo -> Some foo
        | Foo8913.Bar -> None
