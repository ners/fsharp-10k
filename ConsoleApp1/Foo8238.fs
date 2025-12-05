namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8238 =
    | Foo of Foo8237
    | Bar

[<RequireQualifiedAccess>]
module Foo8238 =
    let foo: Foo8238 = Foo8238.Foo Foo8237.foo

    let tryGetFoo (foo: Foo8238) : Foo8237 option =
        match foo with
        | Foo8238.Foo foo -> Some foo
        | Foo8238.Bar -> None
