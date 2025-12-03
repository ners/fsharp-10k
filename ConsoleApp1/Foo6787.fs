namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6787 = Foo of Foo6786 | Bar

[<RequireQualifiedAccess>]
module Foo6787 =
    let foo: Foo6787 = Foo6787.Foo Foo6786.foo
