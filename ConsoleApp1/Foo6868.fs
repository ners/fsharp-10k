namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6868 = Foo of Foo6867 | Bar

[<RequireQualifiedAccess>]
module Foo6868 =
    let foo: Foo6868 = Foo6868.Foo Foo6867.foo
