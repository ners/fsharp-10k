namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8289 = Foo of Foo8288 | Bar

[<RequireQualifiedAccess>]
module Foo8289 =
    let foo: Foo8289 = Foo8289.Foo Foo8288.foo
