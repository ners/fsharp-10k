namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8569 =
    | Foo of Foo8568
    | Bar

[<RequireQualifiedAccess>]
module Foo8569 =
    let foo: Foo8569 = Foo8569.Foo Foo8568.foo

    let tryGetFoo (foo: Foo8569) : Foo8568 option =
        match foo with
        | Foo8569.Foo foo -> Some foo
        | Foo8569.Bar -> None
