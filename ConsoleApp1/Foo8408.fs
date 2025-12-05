namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8408 =
    | Foo of Foo8407
    | Bar

[<RequireQualifiedAccess>]
module Foo8408 =
    let foo: Foo8408 = Foo8408.Foo Foo8407.foo

    let tryGetFoo (foo: Foo8408) : Foo8407 option =
        match foo with
        | Foo8408.Foo foo -> Some foo
        | Foo8408.Bar -> None
