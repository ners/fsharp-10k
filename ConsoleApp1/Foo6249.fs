namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6249 = Foo of Foo6248 | Bar

[<RequireQualifiedAccess>]
module Foo6249 =
    let foo: Foo6249 = Foo6249.Foo Foo6248.foo
