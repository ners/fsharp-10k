namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8630 =
    | Foo of Foo8629
    | Bar

[<RequireQualifiedAccess>]
module Foo8630 =
    let foo: Foo8630 = Foo8630.Foo Foo8629.foo

    let tryGetFoo (foo: Foo8630) : Foo8629 option =
        match foo with
        | Foo8630.Foo foo -> Some foo
        | Foo8630.Bar -> None
