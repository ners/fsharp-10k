namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3177 = Foo of Foo3176 | Bar

[<RequireQualifiedAccess>]
module Foo3177 =
    let foo: Foo3177 = Foo3177.Foo Foo3176.foo
