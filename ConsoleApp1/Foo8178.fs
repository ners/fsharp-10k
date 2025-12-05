namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8178 =
    | Foo of Foo8177
    | Bar

[<RequireQualifiedAccess>]
module Foo8178 =
    let foo: Foo8178 = Foo8178.Foo Foo8177.foo

    let tryGetFoo (foo: Foo8178) : Foo8177 option =
        match foo with
        | Foo8178.Foo foo -> Some foo
        | Foo8178.Bar -> None
