namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8409 =
    | Foo of Foo8408
    | Bar

[<RequireQualifiedAccess>]
module Foo8409 =
    let foo: Foo8409 = Foo8409.Foo Foo8408.foo

    let tryGetFoo (foo: Foo8409) : Foo8408 option =
        match foo with
        | Foo8409.Foo foo -> Some foo
        | Foo8409.Bar -> None
