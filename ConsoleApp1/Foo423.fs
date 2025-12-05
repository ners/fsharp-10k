namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo423 =
    | Foo of Foo422
    | Bar

[<RequireQualifiedAccess>]
module Foo423 =
    let foo: Foo423 = Foo423.Foo Foo422.foo

    let tryGetFoo (foo: Foo423) : Foo422 option =
        match foo with
        | Foo423.Foo foo -> Some foo
        | Foo423.Bar -> None
