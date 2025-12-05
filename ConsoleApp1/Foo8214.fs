namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8214 =
    | Foo of Foo8213
    | Bar

[<RequireQualifiedAccess>]
module Foo8214 =
    let foo: Foo8214 = Foo8214.Foo Foo8213.foo

    let tryGetFoo (foo: Foo8214) : Foo8213 option =
        match foo with
        | Foo8214.Foo foo -> Some foo
        | Foo8214.Bar -> None
