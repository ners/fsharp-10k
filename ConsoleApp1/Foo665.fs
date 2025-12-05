namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo665 =
    | Foo of Foo664
    | Bar

[<RequireQualifiedAccess>]
module Foo665 =
    let foo: Foo665 = Foo665.Foo Foo664.foo

    let tryGetFoo (foo: Foo665) : Foo664 option =
        match foo with
        | Foo665.Foo foo -> Some foo
        | Foo665.Bar -> None
