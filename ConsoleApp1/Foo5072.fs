namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5072 = Foo of Foo5071 | Bar

[<RequireQualifiedAccess>]
module Foo5072 =
    let foo: Foo5072 = Foo5072.Foo Foo5071.foo
