namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8228 =
    | Foo of Foo8227
    | Bar

[<RequireQualifiedAccess>]
module Foo8228 =
    let foo: Foo8228 = Foo8228.Foo Foo8227.foo

    let tryGetFoo (foo: Foo8228) : Foo8227 option =
        match foo with
        | Foo8228.Foo foo -> Some foo
        | Foo8228.Bar -> None
