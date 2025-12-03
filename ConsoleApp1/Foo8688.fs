namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8688 = Foo of Foo8687 | Bar

[<RequireQualifiedAccess>]
module Foo8688 =
    let foo: Foo8688 = Foo8688.Foo Foo8687.foo
