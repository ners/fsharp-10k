namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8237 =
    | Foo of Foo8236
    | Bar

[<RequireQualifiedAccess>]
module Foo8237 =
    let foo: Foo8237 = Foo8237.Foo Foo8236.foo

    let tryGetFoo (foo: Foo8237) : Foo8236 option =
        match foo with
        | Foo8237.Foo foo -> Some foo
        | Foo8237.Bar -> None
