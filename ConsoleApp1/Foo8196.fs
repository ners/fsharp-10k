namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8196 =
    | Foo of Foo8195
    | Bar

[<RequireQualifiedAccess>]
module Foo8196 =
    let foo: Foo8196 = Foo8196.Foo Foo8195.foo

    let tryGetFoo (foo: Foo8196) : Foo8195 option =
        match foo with
        | Foo8196.Foo foo -> Some foo
        | Foo8196.Bar -> None
