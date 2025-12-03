namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3939 = Foo of Foo3938 | Bar

[<RequireQualifiedAccess>]
module Foo3939 =
    let foo: Foo3939 = Foo3939.Foo Foo3938.foo
